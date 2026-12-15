# K-BOT - STATUS, slice ME23 (KBotAdmin, interogari pe baze)

## Registry row

| Slice | What | Status | Worklog |
|---|---|---|---|
| ME23-01 | 10.12.2026: pagina «Interogari pe baze» (doar citire): interogari pe bazele bifate in arbore / cea aleasa / toate, intr-un singur apel (`query-run-many`); rezultat pe interogare si pe baza, grupat pe baza doar cu «TOATE» ales; arbore cu tabelele SURSEI de tras peste text | Build 0/0, nerulat, nevazut; server neurcat | [SLICE-ME23-01](../SLICE-ME23-01-kbotadmin-interogari-pe-baze.md) |
| ME23-02 | 10.12.2026: `KBotSqlBox.PreserveTextUndo`: Ctrl+Z / Ctrl+Y pentru text, nu pentru culori; lipirea si numele trase din arbore sunt cate un pas | Build 0/0, nerulat, nevazut | [SLICE-ME23-02](../SLICE-ME23-02-kbotadmin-ctrl-z-in-editorul-sql.md) |
| ME23-03 | 10.12.2026: butonul «Verifica SQL» (verbul `query-check`, PREPARE fara executie, pe o singura baza) | Build 0/0, nerulat, nevazut; server neurcat | [SLICE-ME23-03](../SLICE-ME23-03-kbotadmin-verifica-sql.md) |
| ME23-04 | 10.12.2026: `KBotSense` (control nou in `KBot.Controls/Sense`): lista de sugestii sub cursor, fara focus; tabele dupa FROM/JOIN, coloane dupa `tabel.` / `alias.`, Ctrl+Space; motorul SQL in `KBotAdmin/Core/SqlSense.vb` | Build 0/0, nerulat, nevazut | [SLICE-ME23-04](../SLICE-ME23-04-kbotadmin-kbotsense-completare-automata.md) |
| ME23-05 | 11.12.2026: DELETE / ALTER TABLE din «Interogari pe baze» (verb nou `query-exec-many`, `admin_exec.py`): confirmare cu instructiunile si bazele, jurnal local `Logs\interogari_baze.log` scris INAINTE de apel (fara jurnal nu se ruleaza), nimic in jurnalul serverului; un text e doar citiri sau doar scrieri | Build 0/0, nerulat, nevazut; server neurcat | [SLICE-ME23-05](../SLICE-ME23-05-kbotadmin-delete-alter-si-jurnal-local.md) |
| ME23-06 | 11.12.2026: bara de interogari: butoane «Query1», «Query2»...; la hover, `KBotToolTip` (AutoPopDelay 0 = ramane cat tii cursorul pe buton) cu interogarea INTEGRALA colorata ca in editor (`KBotSqlBox.ToRichMarkup`, aceleasi token-uri si culori) si numarul de randuri in subsol; `KBotNavList.HoverItemChanged(key, bounds)` nou | Build 0/0, nerulat, nevazut | [SLICE-ME23-06](../SLICE-ME23-06-kbotadmin-bara-de-interogari-query-n-si-eticheta.md) |
| ME23-07 | 14.12.2026: tinta unei rulari: «TOATE BAZELE» ales fara bife = AVACONT_COMUN; bifate = doar cele bifate; DELETE / ALTER refuzate pe AVACONT_COMUN | Build 0/0, nerulat, nevazut; `admin_query.py` neurcat | [SLICE-ME23-07](../SLICE-ME23-07-kbotadmin-tinta-interogarilor-pe-baze.md) |
| ME23-08 | 14.12.2026: orice instructiune (nu doar DELETE / ALTER), si pe AVACONT_COMUN; refuzate doar USE si DROP DATABASE; conexiune separata pe baza; DELIMITER; script lung trimis ca fisier; rezultat «Executie» + «QueryN» | Build 0/0, nerulat, nevazut; server neurcat | [SLICE-ME23-08](../SLICE-ME23-08-kbotadmin-orice-instructiune-in-interogari-pe-baze.md) |

## Open threads

- Serverul: `admin_query.py`, `admin_exec.py` (nou, ME23-05) si `admin_cli.py` se pun de mana; pana atunci pagina primeste «verb necunoscut».
- ME23-04: de vazut pe ecran lista, tastele si culorile in cele trei teme; sursele care sunt subinterogari/CTE nu dau coloane (voit).
- ME23-02: de probat Ctrl+Z / Ctrl+Y dupa recolorare (partea COM e neincercata).
- De vazut pe ecran: bifele din arbore, tragerea coloanelor peste text, gruparea, bara de interogari.
- Regulile de tip ale grilei sunt o copie mai mica a celor din `DbBrowserView`; de unit cand se atinge `DbBrowserView`.
