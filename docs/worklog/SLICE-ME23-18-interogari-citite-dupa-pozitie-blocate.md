# SLICE-ME23-18 - Interogarile citite dupa pozitie: lacat in arbore, editare blocata

18.12.2026. Cerere: interogarile ramase pe citire dupa pozitie (greu de schimbat) sa fie marcate special in editorul din KBOTADMIN si sa nu se
poata edita de acolo.

## Ce s-a facut

- `tools/SqlLocked/generate.py` citeste `PYTHON/` si catalogul si scrie `KBotAdmin/Json/sql_blocate.json` (id -> motiv: `position` = coloanele
  se iau dupa numar sau se despacheteaza in variabile; `unclear` = nu s-a putut urmari; `part` = bucata de interogare cu coloane). Cursor
  `dictionary=True`, rand citit dupa nume sau doar testat ca exista = nu intra pe lista. La indoiala intra pe lista.
- `Server/ApplicationSqlLocked.vb` citeste lista. Lipsa fisierului: toate interogarile care citesc date sunt blocate si apare un avertisment.
- Pagina «SQL aplicatii»: interogarea blocata are lacat in arbore si motivul in tooltip; editorul ei e doar de citit (se poate rula si verifica);
  «Vezi diferenta» e inactiv; vederea unui fisier marcheaza interogarile blocate. `MultiQueryView.EditCatalogSql` are parametrul `k_frozen`.
- FileVersion KBotAdmin 1.2.0.36. Lista se reface dupa orice schimbare de Python (regula in `docs/rules/SQL_APLICATII_CATALOG.md`).

## Stare

- Pe lista: 219 de interogari (133 `position`, 86 `unclear`) in 76 de fisiere. Cele trecute pe nume (plan de cont, sabloane, arbore/sumar/istoric)
  nu sunt pe lista; `forexe/pdf.py` este.
- Build 0 erori; probat de operator. **ÎNCHIS 18.12.2026** (KBOTADMIN nu se publica).
