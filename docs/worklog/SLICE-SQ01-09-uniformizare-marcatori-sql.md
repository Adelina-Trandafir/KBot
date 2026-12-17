# SLICE-SQ01-09 — uniformizarea marcatorilor SQL și a codului Python care îi produce

Plan: [SLICE-SQ01-09-uniformizare-marcatori-sql.md](../PLANS/SLICE-SQ01-09-uniformizare-marcatori-sql.md) ·
Gruparea aprobată: [propunerea de etichete](../SLICE-SQ01-09-propunere-etichete.md) ·
Erori găsite pe parcurs: [lista](../SLICE-SQ01-09-erori-gasite.md)

Ramura locală: `SLICE-SQ01-09-etichete`; reperul dinainte: tagul `inainte-de-etichete`.
Operatorul a cerut (17.12.2026) să fie curățat și Python-ul, pe familii.

## Familia 1 — șirurile de `%s` (17.12.2026)

### Ce s-a schimbat și de ce

- Modul nou `PYTHON/utils/sql_text.py` cu `sql_marks(k_count)`, singurul loc care construiește șirul `%s, %s, ...`.
- Toate formele scrise de mână din codul aplicațiilor folosesc acum `sql_marks`.
- Opt funcții locale identice (`_marks`, `_marcaje`, `_in_clause`) au fost șterse, iar importurile lor din alte fișiere înlocuite.
- Variabilele care țin șirul se numesc `k_marks` (`k_marks_rz`, `k_marks_lg`, `k_marks_2` unde sunt două în aceeași funcție).
- Singura diferență în textul SQL: unde separatorul era `,` fără spațiu, acum este `, `.

### Fișiere

80 de fișiere Python modificate și 1 nou (`utils/sql_text.py`). **Se încarcă pe server toate odată**: un fișier modificat
fără `utils/sql_text.py` nu pornește serverul.

Neatinse intenționat: `routes/migrare` (depreciat), `routes/schema_sync`, `scripts/`, `tests/`, și forma cu parametri
numiți `%(k0)s` din `routes/forexe/ord_edit.py`.

### Verificare (local, în WSL, cu pachetele de pe server)

- Comparație de structură (AST) între codul vechi și cel nou, 80 de fișiere: nicio altă diferență în afară de scrierea
  șirului de `%s`, numele variabilelor și importuri.
- Toate modulele se încarcă la fel ca înainte.
- Testele existente, de două ori fiecare variantă: identic înainte și după (720 trecute, 30 picate, 77 erori, 12 sărite).
  Cele care pică, picau și înainte (vezi lista de erori).

### Rămas

- **Catalogul JSON nu este încă actualizat.** Coordonatele și amprentele fișierelor modificate nu mai corespund, deci
  «Aplică local» din KBOTADMIN va refuza acele interogări până la actualizare. Se face după ultima familie.
- Nimic publicat pe server și nimic înregistrat pentru publicare (așteaptă confirmarea Adelinei).
- Celelalte familii din propunere: blocarea rândurilor, codul fiscal, filtrele, tabelele, coloanele.
