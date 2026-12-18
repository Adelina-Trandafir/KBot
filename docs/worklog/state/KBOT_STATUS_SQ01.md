# KBOT_STATUS — familia SQ01 (SQL din aplicațiile Python)

## Registru

| Slice | Ce este | Stare |
|---|---|---|
| SQ01-01 … SQ01-08 | Inventarul SQL, catalogul JSON «SQL aplicații», regula de întreținere, catalogul de decizie pentru marcatori. Documente: `docs/SLICE-SQ01-*.md`. | închis |
| SQ01-09 | Uniformizarea marcatorilor SQL și a codului Python care îi produce. [Worklog](../SLICE-SQ01-09-uniformizare-marcatori-sql.md). | **ÎNCHIS 18.12.2026**; publicat |
| SQ01-10 | FOREXE, arbore / sumar / istoric: rândurile citite după nume (`cursor(dictionary=True)`). [Worklog](../SLICE-SQ01-10-ecranele-forexe-citire-dupa-nume.md). | **ÎNCHIS 18.12.2026**; probat de operator; publicat |

## Current focus

Nimic deschis. Lucrurile legate: citirea după nume în `AV01-22/23`, urmările din KBOTADMIN în `ME23-15..22`, reparațiile `ME01-58..60`, `VC09-19`, `VC19-02`.

## Open threads

- Erorile vechi nereparate și citirile după poziție rămase (162 în 53 de fișiere, blocate la editare în KBOTADMIN): [lista](../../SLICE-SQ01-09-erori-gasite.md).
- Regula pentru cod nou: `PYTHON/CLAUDE.md` (cursor `dictionary=True`, catalog și lista blocatelor puse la zi în aceeași lucrare).
