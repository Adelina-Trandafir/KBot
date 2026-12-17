# KBOT_STATUS — familia SQ01 (SQL din aplicațiile Python)

## Registru

| Slice | Ce este | Stare |
|---|---|---|
| SQ01-01 … SQ01-08 | Inventarul SQL, catalogul JSON «SQL aplicații», regula de întreținere, catalogul de decizie pentru marcatori. Documente: `docs/SLICE-SQ01-*.md`. | înainte de acest fișier |
| SQ01-09 | Uniformizarea marcatorilor SQL și a codului Python care îi produce. [Worklog](../SLICE-SQ01-09-uniformizare-marcatori-sql.md). | COD GATA, verificat local; nepublicat |
| SQ01-10 | FOREXE, arbore / sumar / istoric: randurile citite dupa nume (`cursor(dictionary=True)`). [Worklog](../SLICE-SQ01-10-ecranele-forexe-citire-dupa-nume.md). | COD GATA, vechi si nou identice local; probat de operator pe copia locala, nepublicat |

## Current focus

SQ01-09, 17.12.2026: Python curățat (`utils/sql_text`: `sql_marks`, `lock_sql`; un nume pentru același rol), catalogul
adus la zi cu etichete, legenda în KBOTADMIN. Pe ramura `SLICE-SQ01-09-etichete`, cu commit; nepublicat, neintegrat în
`master`.

## Open threads

- Proba în program de către Adelina, apoi publicarea: toate fișierele odată, inclusiv `utils/sql_text.py` și catalogul.
- Erorile vechi găsite, nereparate (cinci opresc o funcție): `docs/SLICE-SQ01-09-erori-gasite.md`. Reparația cere slice.
