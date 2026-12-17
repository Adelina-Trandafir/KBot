# SLICE-SQ01-09 — uniformizarea marcatorilor SQL și a codului Python care îi produce

Plan: [SLICE-SQ01-09-uniformizare-marcatori-sql.md](../PLANS/SLICE-SQ01-09-uniformizare-marcatori-sql.md) ·
Gruparea aprobată: [propunerea de etichete](../SLICE-SQ01-09-propunere-etichete.md) ·
Erori găsite pe parcurs: [lista](../SLICE-SQ01-09-erori-gasite.md)

Ramura locală: `SLICE-SQ01-09-etichete`; reperul dinainte: tagul `inainte-de-etichete`.
Operatorul a cerut (17.12.2026) să fie curățat și Python-ul, apoi a permis commit numai pe această ramură.

## Ce s-a schimbat și de ce (17.12.2026)

### Un singur loc pentru bucățile de SQL scrise de multe ori

- Modul nou `PYTHON/utils/sql_text.py`:
  - `sql_marks(k_count)` construiește șirul `%s, %s, ...`. A înlocuit formele scrise de mână și opt funcții locale
    identice (`_marks`, `_marcaje`, `_in_clause`).
  - `lock_sql(k_lock)` dă `" FOR UPDATE"` când se cere blocarea rândurilor, altfel șir gol.
- `routes/admin_cli/facturi_plati_cui.py` folosește `fiscal_sql` și `normalize_cui` din `utils/partner_accounts`
  (copiile lui erau identice).

### Același rol, același nume

Numele ales este cel englezesc deja folosit; `k_` doar unde numele ar fi ambiguu (șirul de marcatori).

| Rol | Nume |
|---|---|
| șirul de `%s` | `k_marks` |
| o condiție `WHERE` / o listă de condiții | `where` / `clauses` |
| tabelă, coloană, listă de coloane, coloană cheie | `table`, `column`, `columns`, `key` |
| perechile de după `SET` | `assignments` |
| legătură `JOIN` | `join` |
| «blochează rândurile» (parametru) | `lock` (înainte `blocheaza`, `for_update`, `locked`) |

Parametrii redenumiți au fost redenumiți și în toate apelurile cu nume. Variabilele cu sens propriu (`extra`, `gone_b`,
`full`, `view`, `header`, `lines` etc.) și cele cu prefixul `p_` au rămas. Restul etichetelor din propunere
(numele de funcții deja comune, constantele) nu cereau schimbări în Python: ele apar doar ca etichete în catalog.

Textul SQL trimis la MariaDB este același; singura diferență: unde separatorul era `,` fără spațiu, acum este `, `.

### Catalogul de interogări

- Coordonate, texte și amprente recalculate din codul nou; `utils/sql_text.py` adăugat la fișiere.
- `placeholder` completat cu etichetele comune, cu `_2`, `_3` când aceeași etichetă stă pe expresii diferite în aceeași
  interogare; `template` și pozițiile `%s` recalculate.
- Cele 25 de definiții «FOR UPDATE» care nu mai există în sursă sunt una singură (`sql-736e1fa8c829344c4970275e`, în
  `lock_sql`), cu toate locurile de apel. Acum sunt **3156 de intrări** (erau 3180) în 333 de fișiere.
- `routes/vercon/report_query.py` era în urma codului dinainte de această lucrare; corectat.

### KBOTADMIN

Fereastra de probă SQL arată în stânga legenda «etichetă = expresia din Python». Versiune 1.2.0.34.

## Fișiere

118 fișiere Python (din care 1 nou), catalogul JSON și `KBotAdmin` (2 fișiere + versiune). **Se încarcă pe server toate
odată**: un fișier modificat fără `utils/sql_text.py` nu pornește serverul. `config.py` neatins.

Neatinse intenționat: `routes/migrare` (depreciat), `routes/schema_sync`, `scripts/`, `tests/`, și forma cu parametri
numiți `%(k0)s` din `routes/forexe/ord_edit.py`.

## Verificare (local, în WSL, cu pachetele de pe server)

- Structura codului (AST) veche și nouă: după aplicarea schimbărilor voite pe codul vechi, **cele două sunt identice**
  în toate fișierele.
- Testele existente, de două ori fiecare variantă: identic înainte și după (720 trecute, 30 picate, 77 erori, 12 sărite).
  Cele care pică, picau și înainte.
- Modulele se încarcă la fel ca înainte; verificarea de nume nedefinite nu are nimic nou.
- Catalog: fiecare poziție, text și amprentă se potrivește cu fișierul; 0 nepotriviri.
- «Aplică local»: codul din KBOTADMIN a pregătit scrierea pentru fiecare interogare, fără să scrie; sursele rezultate
  sunt Python valid. Refuză exact aceleași 92 de cazuri ca înainte.
- `KBotAdmin` compilează (două avertismente vechi).
- **Probă în KBOTADMIN pe baza locală** (`tools/KBotAdminLocal`, o copie care se leagă numai de `127.0.0.1`): catalogul
  se deschide cu 3156 de poziții; o interogare cu etichetă rulează pe `000_DEMO` (147 de rânduri); una cu `FOR UPDATE`
  și doi parametri rulează; «Aplică local» scrie în copie sursa și catalogul. Legenda tăia expresiile lungi: reparat
  (rândurile se întorc). Fereastra a fost condusă din cod, în afara ecranului.

## Rămas

- Nimic publicat pe server și nimic înregistrat pentru publicare (așteaptă proba și confirmarea Adelinei).
- Testele nu acoperă toate rutele atinse (de ex. VERCON): proba în program rămâne necesară.
- Greșelile vechi din lista de erori nu sunt reparate.
