# SLICE-SQ01-09 — uniformizarea marcatorilor SQL și a codului Python care îi produce

**ÎNCHIS 18.12.2026.** Plan: [SLICE-SQ01-09-uniformizare-marcatori-sql.md](../PLANS/SLICE-SQ01-09-uniformizare-marcatori-sql.md) ·
etichete: [Etichetele marcatorilor](../SLICE-SQ01-09-propunere-etichete.md) · erori rămase: [lista](../SLICE-SQ01-09-erori-gasite.md).

## Starea finală

### Un singur loc pentru bucățile de SQL scrise de multe ori

- `PYTHON/utils/sql_text.py`:
  - `sql_marks(k_count)` dă șirul `%s, %s, ...` (a înlocuit formele scrise de mână și opt funcții locale identice);
  - `lock_sql(k_lock)` dă `" FOR UPDATE"` când se cere blocarea rândurilor, altfel șir gol.
- `routes/admin_cli/facturi_plati_cui.py` folosește `fiscal_sql` și `normalize_cui` din `utils/partner_accounts`.

### Același rol, același nume

| Rol | Nume |
|---|---|
| șirul de `%s` | `k_marks` |
| o condiție `WHERE` / o listă de condiții | `where` / `clauses` |
| tabelă, coloană, listă de coloane, coloană cheie | `table`, `column`, `columns`, `key` |
| perechile de după `SET` | `assignments` |
| legătură `JOIN` | `join` |
| «blochează rândurile» (parametru) | `lock` |

Textul SQL trimis la MariaDB este același; singura diferență: unde separatorul era `,` fără spațiu, acum este `, `.
Neatinse intenționat: `routes/migrare` (depreciat), `routes/schema_sync`, `scripts/`, `tests/` și forma cu parametri numiți
`%(k0)s` din `routes/forexe/ord_edit.py`.

### Catalogul de interogări

- Coordonate, texte, amprente și etichete comune (`placeholder`) pun la zi fiecare poziție; `utils/sql_text.py` e între fișiere.
- Cele 25 de definiții «FOR UPDATE» sunt una singură (`sql-736e1fa8c829344c4970275e`, în `lock_sql`), cu toate locurile de apel.
- Regula de întreținere: [SQL_APLICATII_CATALOG.md](../rules/SQL_APLICATII_CATALOG.md). Cum se scrie o interogare nouă: `PYTHON/CLAUDE.md`.

### KBOTADMIN

Pagina «SQL aplicații» lucrează cu etichetele; urmările sunt în SLICE-ME23-15..22 (parametri, tabelul marcatorilor, arborele, lacătul).

## Fișiere

118 fișiere Python (1 nou), catalogul JSON și `KBotAdmin`. Fișierele de server merg împreună: un fișier modificat fără
`utils/sql_text.py` nu pornește serverul. `config.py` neatins.

## Verificare

- Structura codului (AST) veche și nouă, după schimbările voite: identică în toate fișierele.
- Testele existente: aceleași rezultate înainte și după (720 trecute, 30 picate, 77 erori, 12 sărite); cele care pică picau și înainte.
- Catalog: fiecare poziție, text și amprentă se potrivește cu fișierul (0 nepotriviri); «Aplică local» refuză aceleași 92 de cazuri ca înainte.
- Probat în program pe copia locală (`tools/KBotLocal`, `tools/KBotAdminLocal`).
- Publicat pe server și închis în Git.

## Rămas

- Testele nu acoperă toate rutele atinse (de ex. VERCON); după publicare, privire în program.
- Erorile vechi nereparate: [lista](../SLICE-SQ01-09-erori-gasite.md).
- Citirile după poziție rămase în Python (162 în 53 de fișiere) nu se migrează; interogările lor sunt blocate la editare în KBOTADMIN (ME23-18).
