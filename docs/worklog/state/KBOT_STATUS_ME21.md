# K-BOT - STATUS, slice ME21 (KBotAdmin, sincronizarea de schema)

## Registry row

| Slice | What | Status | Worklog |
|---|---|---|---|
| ME21-01 | 03.12.2026: sincronizarea de schema din KBotAdmin (a) masoara unde se duce timpul (linii `timp:` pe fiecare baza), (b) compara doar tabelele interogarii si cele legate prin chei (`--tables`), (c) executa planul confirmat, nu un plan recalculat (`--run-plan <amprenta>`, cod 4 daca planul s-a schimbat) | Built (KBotAdmin 0/0, Python `py_compile` curat); a) si c) RULATE de Adelina pe server (03.12.2026, pagina «Sincronizare», 234 reusite / 0 esuate); b) `--tables` inca nerulat | [ME21-01](../SLICE-ME21-01-schema-sync-limitat-si-plan-confirmat.md) |

## Open threads

- Fisierele Python sunt puse pe server de Adelina (03.12.2026). Ramas de rulat: «Interogare pe SURSA» > «Sincronizeaza unitatile» (b, `--tables`).
- Masurat: costul planului complet e citirea schemei, ~3.7 s pe baza (~100 s pe 26 de baze); verificarea datelor 0.0 s. Cele 34 s de la `001_GR23` nu s-au repetat, cauza necunoscuta.
- Nemasurat inca: care din cele 4 interogari `information_schema` din `read_schema` costa cei ~3.7 s.
- `schema_diff.py` peste ~1000 de linii (1016 + ~60): de impartit intr-o felie proprie (`build_diff` este importat si din `admin_cli.py`).
- Limita (b): o cheie straina doar din tinta, spre un tabel din domeniu, nu e vazuta de comparatia limitata.
