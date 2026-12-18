# SLICE-0097-20 - unitatea fiecarei cereri a robotului, verificata de server

**Inchis 18.12.2026: serverul probat pe baza locala, clientul rulat si verificat de operator. Fisierele de server le urca operatorul.**

Cererea operatorului (18.12.2026). Plan: `docs/PLANS/PLAN_UNITATE_PE_CERERE.md`. Continua 0097-19 (tinta fixata in aplicatie): acum
serverul primeste tinta pe fiecare cerere si o verifica.

## Ce s-a schimbat

**Client**
- `KBot.Api/UnitHeaderHandler.vb` (nou): `DelegatingHandler` care, cat ruleaza o operatie din coada (`WorkScope.Current`), pune pe
  cerere `X-Unit: <unitatea operatiei>`. In afara unei operatii nu pune nimic. Inregistrat in `Program.vb`, intre `ServerGateHandler`
  si `HttpClientHandler`.

**Server (PYTHON)**
- `routes/auth/unit_access.py` (nou): `context_for_unit(user, unit, token)` -> `{DbName, NumeUnitate, CF, Role}` sau `None`. O interogare noua pe
  `AVACONT_COMUN` (`SELECT UU.DC AS DC, UU.Rol AS Rol, U.NumeUnitate AS NumeUnitate, U.CF AS CF FROM Unitati_Utilizatori AS UU INNER JOIN
  Unitati AS U ON U.DC = UU.DC WHERE UU.UN = %s AND UU.DC = %s`), `dictionary=True`, citita pe nume, un literal, doar `%s`. Raspunsul se tine in
  nota `unit:<DC>` a tokenului, TTL 24 h (practic pe durata sesiunii; operator, 18.12.2026). Refuzul nu se tine in cache.
- `routes/auth/guard.py`: `_apply_unit_header`. Fara antet / antet egal cu unitatea sesiunii / rute `/api/auth/*`: nimic. Antet cu alta
  unitate la care utilizatorul are acces: `g.session` = COPIE (`dataclasses.replace`) cu `db_name` si `ctx` ale acelei unitati; sesiunea din
  `STORE` nu se atinge. Fara acces sau nume de forma gresita: 403 (`CONTEXT_MISMATCH`). AVACONT_COMUN necitibil: 503.
- `routes/forexe/angajamente.py`: `GET /api/forexe/angajamente` si `POST .../upsert` raspund 409 daca `db_name` din cerere nu e unitatea efectiva a
  sesiunii (cea din `X-Unit` sau cea a tokenului). Singurul apelant e `ApiClient` din K-BOT.
- `routes/forexe/angajament_dump.py`: neatins (decizia operatorului).
- Catalogul SQL: `PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json` - intrare noua `sql-e153ef20343593601940c3da`, coordonatele si amprentele
  celor 9 intrari din `angajamente.py` refacute (19 blocuri de coordonate), `files[]`, `counts`, `applications[]`, `parameter_selectors.counts`.
  `KBotAdmin/Json/sql_blocate.json`: regenerat, NESCHIMBAT (interogarea e citita pe nume). `KBotAdmin/Json/sql_inlocuiri.json` si `docs/SQL_INLOCUIRI.md`:
  regenerate in WSL pe baza locala.

## Verificare (doar pe baza LOCALA, WSL `000_DEMO`, copia `/root/kbot/PYTHON`; nicio scriere)

Cereri prin clientul de test Flask, cu un utilizator care are mai multe unitati (`avataruxxx@yahoo.com`), toate cum trebuia:
fara antet 200; `db_name` != sesiune 409; antet = alta unitate cu acces: 200 si sesiunea din store ramasa pe unitatea veche; `db_name` != antet 409; antet fara
acces 403; antet cu forma gresita 403; antet cu litere mici 200; `/api/auth/my-units` ignora antetul 200; upsert cu 0 randuri 200 / 409 / 409; fara token 401;
dupa prima cerere pe o unitate, cererile urmatoare nu mai citesc `AVACONT_COMUN` (0 citiri), nota din store are contextul unitatii.
Scriptul: scratchpad-ul sesiunii (nu e in repo; nu e test scris in proiect).

## Fisiere atinse

`PYTHON/routes/auth/unit_access.py` (nou), `PYTHON/routes/auth/guard.py`, `PYTHON/routes/forexe/angajamente.py`,
`PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json`, `KBotAdmin/Json/sql_inlocuiri.json`, `docs/SQL_INLOCUIRI.md`;
`src/KBot.Api/UnitHeaderHandler.vb` (nou), `src/KBot.App/Program.vb`. Anulare: `_undo/0097-20/undo.ps1` (primul, apoi 0097-19, apoi 0097-18).

## De urcat pe server (le urca operatorul; nu am facut deploy)

`PYTHON/routes/auth/unit_access.py`, `PYTHON/routes/auth/guard.py`, `PYTHON/routes/forexe/angajamente.py`. Nicio modificare de schema: nimic de rulat in MariaDB.
Catalogul + `sql_inlocuiri.json` merg cu KBOTADMIN. Aplicatia noua pe server vechi: antetul e ignorat (ramane comportamentul din 0097-19). Serverul nou cu aplicatia
veche: fara antet nimic nu se schimba, dar `angajamente` raspunde 409 daca `db_name` != unitatea tokenului (aplicatia veche trimite unitatea sesiunii: se potrivesc).

## Neverificat / lasat

- Clientul (`UnitHeaderHandler`): compileaza (0 erori, 0 avertismente, in copie), dar NU l-am rulat: nu am vazut antetul plecand pe retea.
- Cu Redis real: nota de acces se serializeaza ca JSON (ca celelalte note); aici am rulat doar `SessionStore` din memorie.
- `sql_inlocuiri.json` / `SQL_INLOCUIRI.md` au schimbat si alte linii decat cele ale lui 0097-20 (numere de linie, 608 -> 607 interogari cu `{{...}}`): sunt
  rezultatul generatorului pe arborele de acum (alte lucrari in curs), nu l-am corectat de mana.
- Refuzul schimbarii unitatii cat coada are ceva (0097-19) ramane: sesiunea FOREXE a robotului apartine unitatii.

## Corectura mesajelor (18.12.2026)

- 409 din `angajamente.py`: mesaj in romana normala, in forma de politete a celorlalte («Reveniti la unitatea in care ati pornit operatia»).
- `KbotForm.vb` `ContextMismatchError` (403 `CONTEXT_MISMATCH`, care acum poate veni si din `X-Unit`): fara codul tehnic si fara «defect».
- Catalogul SQL refacut dupa schimbarea de text din `angajamente.py`; `sql_inlocuiri` regenerat; probele locale repetate, toate trec.
- Sarcina din coada care nu mai ruleaza pentru ca s-a schimbat unitatea arata acum si o fereastra de mesaj («...nu a rulat: unitatea s-a schimbat de cand a intrat in coada. Cereti operatia din nou, pe unitatea dorita.»), nu doar linia din consola: `RobotQueue` are parametrul optional `notify`, dat de `KbotForm`. Build 0/0 in copie; nerulat pe ecran.
