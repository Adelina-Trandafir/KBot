# SLICE-JRN1-02 - jurnalul operatiilor

Etapa 2 din [planul JRN0](../PLANS/PLAN_JRN0_JURNAL_OPERATII.md).

## Ce s-a schimbat si de ce

- Tabela `AVACONT_JURNAL.JRN_Operations`: un rand pe operatie, scris la inceput si completat la sfarsit (o operatie cazuta la mijloc ramane, fara `EndedAt`).
- Flask (`utils/journal_ops.py`, pornit din `main.py`): fiecare `POST` / `PUT` / `PATCH` / `DELETE`, reusit sau nu, cu ruta, aplicatia, IP-ul, ce s-a trimis (fara secrete, fara fisiere, taiat la 256 KB), utilizatorul, baza, calculatorul, codul raspunsului si eroarea. Raman afara clientul Access (X-Api-Key) si `POST /api/vizita`.
- `utils/database.py`: conexiunile K-BOT deschise in cerere primesc `@jrn_op` / `@jrn_user`, deci randurile din `JRN_Rows` (JRN1-01) arata operatia lor.
- KBotAdmin (`routes/admin_cli/admin_ops.py`): fiecare comanda care scrie are randul ei (KBOTADMIN / CLI, codul de iesire); conexiunile ei sunt marcate prin `schema_common.connect()`. Golirile VERCON / AVACONT, clona DEMO si importul MF scriu doar operatia (`@jrn_skip = 1`).
- Jurnalul nu opreste nimic: o scriere esuata ajunge in `api_server.log` (sau pe stderr la KBotAdmin); lipsa bazei se spune o singura data pe proces.

## Fisiere

- `sql/JRN1_02_jurnal_operatii.sql` (nou)
- `PYTHON/utils/journal_ops.py` (nou)
- `PYTHON/utils/database.py`, `PYTHON/main.py`
- `PYTHON/routes/admin_cli/admin_ops.py` (nou), `PYTHON/routes/admin_cli/admin_cli.py` (`main`)
- `PYTHON/routes/schema_sync/schema_common.py` (`connect`)
- `docs/PLANS/PLAN_JRN0_JURNAL_OPERATII.md`

## Probe

`py_compile` curat. Nimic rulat.

## Neverificat / ramas

- Nicio cerere nu a trecut prin hook-uri. De urmarit la proba: ca o cerere cu fisier (multipart) si una JSON ajung neatinse la ruta dupa ce jurnalul le-a citit corpul.
- O conexiune in plus pe fiecare cerere care scrie (spre `AVACONT_JURNAL`); timpul nu e masurat.
- Cheile `cod` nu se scot din corpul trimis (ar sterge `CodAngajament`, `CodFiscal`); codurile de autentificare sunt ferite prin ruta (corpul nu se pastreaza deloc pe rutele de autentificare).
- Rutele publice care scriu (inregistrare, detalii, ajutor) intra si ele, fara utilizator.
- Migratoarele VB (`@jrn_skip` + randul lor de operatie) raman pentru etapa 3.
