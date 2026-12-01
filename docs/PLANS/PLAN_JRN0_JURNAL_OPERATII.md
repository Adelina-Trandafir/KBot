# Plan JRN0 - jurnal de operatii si recuperare din erori

Ceruta de operator la 29.11.2026. `JRN0-01` = planul; constructia: `JRN1-01` = etapa 1, `JRN1-02` = etapa 2 (numere date de operator). Progresul sta in [KBOT_STATUS_JRN0](../worklog/state/KBOT_STATUS_JRN0.md).

## Scop

Un jurnal cat mai complet al operatiilor, din care sa se poata remedia sau recupera erori: cine, ce, cand, ce era inainte si ce a ramas dupa.

## Hotarari ale operatorului (29.11.2026)

- Doua straturi: jurnalul operatiilor (din aplicatie) si jurnalul randurilor (triggere in baza de date).
- Triggerele sunt GENERATE din structura tabelelor si tinute la zi de o VERIFICARE AUTOMATA: se compara triggerul care ar trebui sa existe cu cel existent, iar ce difera se reface. Nimic nu citeste sau analizeaza textul SQL al triggerelor.
- Varianta cu un strat in Python, prin care sa treaca toate scrierile, a fost cantarita si respinsa: circa 520 de comenzi de scriere, din care circa 70 compuse, pentru care stratul nu poate afla singur randurile vechi.
- Recuperarea: pagina in KBotAdmin care da un script; scriptul il ruleaza operatorul. Nimic nu scrie singur in baza vie.
- Aplicatiile de pe serverul nou (K-BOT, E-Factura, VERCON, AVACONT, ADECHIT). Serverul vechi, pe care scrie Access, ramane afara. Baza `FISCOLINO` NU intra.
- Randurile vechi/noi se pastreaza 12 luni; lista operatiilor fara limita.
- Migrarile intra doar ca operatie, fara randuri.
- Fisierele (PDF, imagini, XML) NU intra in jurnal deloc, nici ca amprenta.
- SQL dat de mana de utilizatori nu exista (nu au acces), deci nu e un caz de acoperit.
- Structura bazelor se schimba DOAR pe caile din etapa 3; alta cale nu exista.
- `TRUNCATE` / `DROP`: raman pe seama copiilor si a jurnalului binar al serverului.

## Ce exista deja (verificat in cod si in `MariaDB_Schema/`)

- `AVACONT_COMUN.Jurnal`, scris de `routes/actiuni.py` (lista fixa de rute, numai reusite, o propozitie) si de `admin_cli`. Ramane neschimbat: panoul «actiuni recente» il citeste.
- `VC_Audit` (VERCON, inainte / dupa). Ramane neschimbat.
- Copiile locale KBotAdmin (ME02), manuale.
- Jurnalul binar: oprit (`log_bin = OFF`, `binlog_format = MIXED`, `expire_logs_days = 10`; rezultat trimis de operator, presupus de pe serverul nou).

## Etape

Numerele de subfelie le da operatorul. Ordinea de mai jos e ordinea in care se pot construi.

### Etapa 0 - jurnalul binar (o face operatorul pe server)

Fisier de configurare NOU in dosarul de configurare MariaDB al serverului, apoi repornire (scurta intrerupere):

```ini
[mariadb]
log_bin                          = mariadb-bin
binlog_format                    = ROW
expire_logs_days                 = 30
max_binlog_size                  = 100M
log_bin_trust_function_creators  = 1
```

- `ROW` pastreaza randurile schimbate, nu textul comenzii; se pot citi cu `mariadb-binlog --verbose`. Ocupa mai mult, mai ales la PDF-uri: se verifica intai spatiul liber.
- `expire_logs_days` trebuie sa acopere distanta dintre doua copii. Copiile sunt manuale, deci 30 in loc de 10.
- `log_bin_trust_function_creators = 1` e obligatoriu: cu jurnalul binar pornit, un cont fara `SUPER` (AVACONT, dupa `sql/0076_avacont_drepturi.sql`) nu poate crea triggere.
- Jurnalul binar sta pe acelasi disc cu baza: apara de greseli, nu de pierderea discului.
- Recuperare la un moment: o copie completa + jurnalul binar de la momentul copiei. Copiile de azi nu retin pozitia din jurnalul binar, deci reluarea se face dupa data si ora.

### Etapa 1 - generatorul, verificarea si proba pe 000_DEMO

Prima, pentru ca raspunde la intrebarile de care depinde restul.

**Baza** `AVACONT_JURNAL`, separata, `utf8mb3_general_ci`. O singura baza pentru toate: nu intra in copiile unitatilor, nu trece prin sincronizarea de schema, curatarea se face intr-un loc. Script `sql/` rulat de operator ca root: creare + drepturi pentru AVACONT pe ea, plus `TRIGGER` pe `AVACONT_COMUN` (in `sql/0076` nu apare).

**`JRN_Rows`**: `IdRow` bigint, `OpKey`, `UserName`, `ChangedAt` datetime(3), `DbName`, `TableName`, `Action` (A / M / S), `FromCascade`, `RowKey` (JSON cu cheia primara), `OldValues`, `NewValues` (JSON), `DbAccount`, `ConnectionId`, `CreatedAt`, `UpdatedAt`. Index pe (`DbName`, `TableName`, `RowKey`), pe `OpKey` si pe `ChangedAt`.

**Unde:** bazele de unitate (trei cifre la inceput, deci si `000_DEMO`) si `AVACONT_COMUN`. NU pe `AVACONT_SURSA`: provizionarea refuza un sablon cu triggere, iar baza noua le primeste de la verificare.

**Generatorul** (`routes/admin_cli/journal_triggers.py`) citeste `information_schema` din baza tinta: coloane, cheie primara, legaturi in cascada. Nume: `trg_jrn_<tabel>_ai` (AFTER INSERT) / `_au` (AFTER UPDATE) / `_bd` (BEFORE DELETE: copiii din cascada se citesc inainte sa dispara). O tabela exclusa care sterge in cascada randuri din tabele cu jurnal primeste doar `_bd`, cu copiii.

- La modificare se scrie doar daca s-a schimbat o coloana pastrata, comparata cu `BINARY` (altfel `abc` -> `ABC` ar parea neschimbat). Se pastreaza randul intreg, vechi si nou.
- `@jrn_skip = 1` opreste scrierea (migratoare, importuri unice). `@jrn_op` si `@jrn_user` leaga randul de operatie (etapa 2).
- Scrieri din afara aplicatiei: `OpKey` gol, raman contul bazei si numarul conexiunii.
- **Plasa:** corpul triggerului are `DECLARE CONTINUE HANDLER FOR SQLEXCEPTION`, deci o scriere esuata in jurnal (disc plin, tabel sau drept lipsa) nu opreste salvarea. Fiecare caz prins se numara in `@jrn_failed` (variabila de sesiune; deocamdata nu o citeste nimic).
- **Cascade:** MariaDB nu porneste triggere pe randurile schimbate de o cheie externa. `AVACONT_SURSA` are 95 de legaturi `ON DELETE CASCADE` (pana la 4 niveluri) si 4 `SET NULL`. Triggerul `BEFORE DELETE` al parintelui scrie el copiii (`FromCascade = 1`), pe tot lantul. Acelasi rand atins pe doua cai se numara o data la recuperare. `ON UPDATE CASCADE` nu se scrie: refacerea cheii parintelui reface si copiii.

**Verificarea** (`journal-check`, `journal-install`, `journal-remove`), pe o baza sau pe toate:

1. Genereaza textul pe care l-ar avea fiecare trigger din structura de acum; amprenta lui (`Signature`) cuprinde si versiunea generatorului, baza si tabela.
2. Citeste `information_schema.TRIGGERS` (doar `trg_jrn_*`) si `AVACONT_JURNAL.JRN_Triggers` (ce s-a instalat: `Signature` + amprenta corpului pastrat de server + tabelele citite, adica dictionarul tabel -> triggere).
3. Un trigger e la zi cand exista, amprenta inregistrata e egala cu cea generata acum si corpul de pe server are amprenta inregistrata. Ce lipseste, e in urma sau e in plus se sterge si se creeaza din nou («aplica»).

Comparatia prinde: coloana adaugata / stearsa / redenumita, tabel nou, cascada noua sau scoasa, si baza copiata care scrie inca numele bazei sursa. Triggerele altora (de ex. `trg_VC_Gestiune_immutable`) nu se ating.

In KBotAdmin, pagina «Triggere» din «Baze de date» (SLICE-ME07-01): reviziile schemei de triggere (generate din `AVACONT_SURSA`, cu slice-ul care le-a adus: generatorul si / sau interogarile pe SURSA care au atins tabelele), starea pe fiecare baza (unitatile si `AVACONT_COMUN`), «Aplica» pe baza aleasa in arbore sau pe toate, cu progres in timp real, «Scoate» pe o baza, ultimele randuri din jurnal. Verbul `journal-triggers` ramane pentru linia de comanda. Daca jurnalul binar e pornit fara `log_bin_trust_function_creators = 1`, «Aplica» refuza cu mesaj.

`vercon_bc_delete.py` si `vercon_oi_golire.py`, care refuza o baza cu triggere de stergere, ignora `trg_jrn_`.

**Excluderi:**

- Coloane de fisier: toate `blob` / `binary`, plus `FX_DDF_REV_ATT.DateFisier`, `FX_DDF_REV_PRT.DateFisier`, `FX_ORD_ATT.Imagine`, `FX_Receptii_IMG.IMG`, `FX_Rezervarii_IMG.IMG`, `FX_Extrase_F.XML`.
- Secrete: `AD_EXTRASE_EMAIL.PAROLA`, `EF_Token.AccessTokenCrypt` / `RefreshTokenCrypt`, `FX_Inregistrari.ParolaHash` / `Payload`. Conturile si autentificarea din `AVACONT_COMUN` se verifica coloana cu coloana la scrierea generatorului.
- Tabele intregi: `FX_PDF_BUCATI` (continut de fisier), blocaje si temporare (`AD_Lock`, `FX_NumberLock`, `VC_ContextLock`, `AD_PortalChallenges`, `EF_TokenStart`), jurnale si depozite de raspunsuri (`Jurnal`, `FX_LoginLog`, `FX_RaportErori`, `schema_diff_*`, `VC_Audit`, `VC_Operations`, `AD_Operations`, `Interogari_Unice`), trafic fara date (`Vizite_Site`, `CHAT_CITIRI`, `FX_AjutorIntrebari`), resturi de migrare (`mig_*`, `tbl_rename_map`), orice tabela fara cheie primara (de ex. `_snap_clsf`).
- Lista sta intr-un singur loc in generator; o schimbare a ei se aplica la urmatoarea verificare.

**Proba pe `000_DEMO`**, inainte de orice alta baza:

1. Adaugare, modificare, stergere, cu valorile vechi/noi corecte (forma `double`, `decimal`, `datetime(3)` in JSON; serverul e MariaDB 10.11.14, verificat 29.11.2026).
2. Stergere cu cascada pe 4 niveluri.
3. Tabelul `AVACONT_JURNAL.JRN_Rows` redenumit temporar: salvarea trebuie sa mearga.
4. Timpul in plus la o preluare mare din FOREXE (`forexe_timing.log`).

### Etapa 2 - jurnalul operatiilor

`JRN_Operations` (un rand pe operatie): `OpKey` char(32), `StartedAt`, `EndedAt`, `DurationMs`, `UserName`, `DbName`, `MachineName`, `Ip`, `AppName`, `Method`, `Route`, `Path`, `RequestBody`, `StatusCode`, `ErrorText`, `RequestId`, `CreatedAt`, `UpdatedAt`.

Cod: `utils/journal_ops.py` (Flask), `routes/admin_cli/admin_ops.py` (KBotAdmin).

- Fiecare cerere `POST` / `PUT` / `PATCH` / `DELETE` are randul ei, scris la INCEPUT si completat la sfarsit: o cadere la mijloc lasa operatia vizibila, fara rezultat. Intra si esecurile, cu mesajul. Raman afara clientul vechi Access (X-Api-Key, serverul lui nu e jurnalizat) si `POST /api/vizita` (vizita pe site, nu date).
- Utilizatorul vine din `g.session` (K-BOT) sau `g.portal` (web).
- Datele trimise: valorile cheilor care numesc o parola / token / secret / otp / cheie API se scot; rutele de autentificare, parola, token, certificat si inregistrare nu pastreaza corpul; fisierele si sirurile base64 lungi devin `[fisier omis]`; peste 256 KB se taie si se marcheaza. Cheile `cod` NU se scot: ar sterge `CodAngajament`, `CodFiscal` etc.
- Caracterele care nu incap in utf8mb3 se inlocuiesc inainte de scriere.
- Daca scrierea operatiei esueaza, cererea continua; esecul ajunge in `api_server.log` (lipsa bazei sau a tabelei se spune o singura data).
- `utils/database.py` pune `@jrn_op` si `@jrn_user` pe conexiunile `get_kbot_connection` si `get_kbot_provisioning_connection` deschise in cerere.
- Comenzile de scriere din `admin_cli` (KBotAdmin) au si ele randul lor (`AppName` KBOTADMIN, `Method` CLI, `StatusCode` = codul de iesire); `schema_common.connect()` pune `@jrn_op` / `@jrn_user` cat ruleaza comanda. Golirile VERCON / AVACONT, clona DEMO si importul MF pun `@jrn_skip = 1`: intra ca o singura operatie, fara randuri.

### Etapa 3 - legarea verificarii de locurile care schimba structura

Locurile au fost cautate in cod (29.11.2026):

| Loc | Ce face | Ce se adauga |
|---|---|---|
| sincronizarea de schema (`routes/schema_sync/`) | `ALTER` pe bazele de unitate | sterge `trg_jrn_` ale tabelului -> `ALTER` -> verificarea pe tabel si pe parintii lui din cascade |
| scripturile unice (`routes/one_time/runner.py`) | pot contine `ALTER` | aceeasi ordine; verificarea pe baza, dupa rulare |
| `inregistrare/provizionare.py` | baza noua | verificarea dupa creare |
| `KBot.Migrator` (`TargetServer.vb`) | creeaza tabele noi (`AutoIncrementStep.vb` schimba doar contorul de ID, fara efect) | verificarea din KBotAdmin dupa rulare |
| `scripts/copy_db_to_demo.sh`, dumpurile din `schema_execute.py` | duc triggerele cu numele bazei sursa | verificarea pe baza tinta le reface |
| export SQL din copii (`admin_snapshot.py`) | baza de proba `zz_*` | nu duce `trg_jrn_` |
| `KBot.Migrator`, `AVC.Migrator`, `VRC.Migrator` | milioane de randuri | `@jrn_skip = 1` pe conexiunile lor + un rand de operatie pe rulare |

Pagina «Triggere» din KBotAdmin (ME07-01) arata ce lipseste / e in urma / e in plus pe fiecare baza si le aduce la zi; etapa 3 leaga doar verificarea de locurile de mai sus.

### Etapa 4 - pagina de recuperare din KBotAdmin

- Cautare dupa baza, utilizator, interval, tabel, cheie de rand.
- O operatie -> randurile ei -> diferenta camp cu camp; un rand -> toata istoria lui.
- «Script de refacere»: in ordine inversa, intr-o singura tranzactie, cu ID-urile pastrate. Inainte de fiecare pas verifica daca randul e inca asa cum l-a lasat operatia; daca nu, se opreste si numeste randul.
- Un rand sters care avea coloane de fisier se reface fara ele; scriptul spune care sunt, iar continutul se ia din copii. Daca o coloana obligatorie e de fisier, scriptul nu poate reface randul singur si o spune.
- Datele trimise si randurile se arata, nu se aplica.

### Etapa 5 - curatarea

Buton in KBotAdmin: sterge din `JRN_Rows` ce e mai vechi de 12 luni, cu numarul de randuri aratat inainte. `JRN_Operations` nu se sterge. Pagina arata si marimea bazei jurnalului.

## Ce nu acopera

- Ce s-a intamplat inainte de instalare.
- `TRUNCATE`, `DROP`, schimbari de structura: copii + jurnal binar.
- Continutul fisierelor: copii.
- Serverul vechi (Access), baza `FISCOLINO`.
